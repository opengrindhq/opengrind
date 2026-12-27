You are given `lines`, a list of entries from a web server's access log. Each line records one response, in this order:

1. The IP address of the client that sent the request.
2. Two dashes, then the time in square brackets.
3. The request, in double quotes.
4. The HTTP status code, a three-digit number.
5. The size of the response.

A status from 500 to 599 is a server error. Return the IP addresses that got at least one server error.

Each IP address appears once in the result, in any order. If no line has a server error, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= lines.length <= 10^5`
- Each line is at most 200 characters.
- Each IP address is in dotted form, such as `10.0.0.1`.
- A request can contain spaces, but never a double quote.
- One space separates each part of a line from the next.
- Lines may repeat.
