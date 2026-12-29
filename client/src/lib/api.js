// Calls the API and returns the JSON body (null when there is none). Throws an Error with a readable message.
export async function api(url, { method = 'GET', body } = {}) {
    let response
    try {
        response = await fetch(url, {
            method,
            headers: {
                'Content-Type': 'application/json',
                // Lets the server know which day it is for the user
                'X-Timezone-Offset': String(new Date().getTimezoneOffset()),
            },
            body: body ? JSON.stringify(body) : undefined,
        })
    } catch {
        throw new Error('Could not reach the server.')
    }

    if (response.ok) {
        return response.status === 204 ? null : response.json()
    }

    // The session ran out, so start over at the login page
    if (response.status === 401) {
        window.location.assign('/login')
        throw new Error('Your session has expired. Sign in again.')
    }

    const problem = await response.json().catch(() => ({}))
    throw new Error(problem.detail ?? Object.values(problem.errors ?? {})[0]?.[0] ?? 'Something went wrong. Try again.')
}
