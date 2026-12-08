Model one browser tab. It starts on a homepage, and it keeps a history of the pages it has been on, in order. You can move back through that history or forward again.

Build a class `BrowserHistory` with these members:

- A constructor that takes the homepage, which is the page the tab starts on.
- `visit(url)`: go to `url` from the current page. Any pages that were ahead of the current page are removed, because they can no longer be reached.
- `back(steps)`: move back up to `steps` pages. If fewer pages lie behind, stop at the first page. Return the page you end on.
- `forward(steps)`: move forward up to `steps` pages. If fewer pages lie ahead, stop at the last page. Return the page you end on.

## Constraints

- `1 <= homepage.length <= 20`
- `1 <= url.length <= 20`
- `1 <= steps <= 100`
- `homepage` and `url` use only `.` and lowercase English letters.
- At most 5000 calls are made to `visit`, `back` and `forward`.
