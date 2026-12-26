An event emitter lets listeners sign up for named events and reports which of them run when an event fires. Here a listener is just an integer id, and firing an event returns the ids that run.

Implement the class `EventEmitter`:

- `EventEmitter()` makes an emitter with no listeners.
- `subscribe(event, listener_id)` adds a listener with id `listener_id` to `event`. It runs on every emit of `event` until it is removed.
- `once(event, listener_id)` adds a listener with id `listener_id` to `event` that runs only on the next emit of `event`. After that emit it is removed.
- `off(event, listener_id)` removes one listener with id `listener_id` from `event`: the earliest added of those still attached, whether it came from `subscribe` or `once`. It returns `true` if it removed one, and `false` if `event` has no listener with that id, including when `event` has never had a listener.
- `emit(event)` fires `event`. It returns the ids of all listeners attached to `event`, in the order they were added, then removes the ones added with `once`. An event with no listeners returns an empty list.
- `listener_count(event)` returns how many listeners are attached to `event` right now. A `once` listener counts until the emit that runs it.

Some rules pin the answers down:

- Each call to `subscribe` or `once` adds a separate listener, even when the same id is already attached to that event. A listener added twice runs twice on each emit, and `off` removes one copy at a time.
- The order is the order the listeners were added, across `subscribe` and `once` together. It has nothing to do with the ids' values. A listener removed by `off` and added again goes to the end.
- Events are independent. A call on one event never changes another, and two different names are two different events.

<figure data-figure="question"></figure>

## Constraints

- At most `10^5` calls in total to `subscribe`, `once`, `off`, `emit` and `listener_count`.
- At most `10^3` distinct event names.
- Each event name has 1 to 20 lowercase English letters.
- `0 <= listener_id <= 10^9`
- At most `10^3` listeners are attached to one event at any time.
