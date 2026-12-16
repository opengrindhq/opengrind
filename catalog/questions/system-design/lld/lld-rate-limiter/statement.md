Design a rate limiter: a small library that a web service asks, for every request, whether this caller may go ahead now. A caller gets a set number of requests in a stretch of time, such as 3 in 10 seconds. A request past that is refused, and a refused request uses nothing up.

A caller can see how many requests it has left, and a refused one is told how many seconds to wait. Some kinds of caller get a higher limit than others, and a limit can change while the service runs. The way requests are counted will change too, and a switch must not forget what callers have already sent.

Times are whole seconds. They come in with each call and never go backwards.

Say which classes you would write, what you remember about each caller, and where its limit lives. Say how a new way of counting is added, and what happens when two requests arrive at the same moment.
