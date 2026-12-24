Model one browser tab. It opens on a homepage and remembers the pages it visits, so you can move back and forward through them.

Implement the `BrowserHistory` class:

- `BrowserHistory(homepage)` opens the tab on `homepage`.
- `visit(url)` goes from the current page to `url`. Every page ahead of the current one is removed for good.
- `back(steps)` moves back `steps` pages, or to the first page if fewer are behind. It returns the page it ends on.
- `forward(steps)` moves forward `steps` pages, or to the last page if fewer are ahead. It returns the page it ends on.

The picture shows the calls of the fourth example, with the page or the number of steps each one is given.

<figure data-figure="question"></figure>

The same page may be visited more than once. Each visit counts as a new page in the history.

## Constraints

- `1 <= homepage.length <= 20`
- `1 <= url.length <= 20`
- `1 <= steps <= 100`
- `homepage` and `url` use only `.` and lowercase English letters.
- At most `5000` calls are made to `visit`, `back` and `forward` in total.
