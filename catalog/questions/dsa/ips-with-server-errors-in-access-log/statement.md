Each line is one entry from a web server access log in the common format. The client's IP address comes first. The request is in double quotes, and the HTTP status code comes right after the closing quote, followed by the size of the response.

Return the IP addresses that got at least one response with a 5xx status code, meaning a status from 500 to 599. Each IP address appears once in the result. The order of the result does not matter.

## Constraints

- `1 <= lines.length <= 10^5`
- Each line is at most 200 characters.
- Each IP address is in dotted form, such as `10.0.0.1`.
- No request contains a double quote.
