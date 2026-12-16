## The question {#question}

A theatre wants to hang coats on numbered hooks.

{{figure: question}}

## What we're building {#scope}

A coat goes on the lowest free hook, and comes back by its number.

## Step 1: One rack owns the hooks {#rack}

> Think first: Who knows which hooks are free?

The rack does, so it finds the hook itself.

{{code: Rack.hang}}

## Step 2: Hand a coat back {#collect}

> Think first: What happens to the hook?

Taking a coat empties its hook. Asha's coat hung on hook 0, so the next one goes there.

| Call | Hook 0 holds |
|---|---|
| `leave("Asha")` | Asha |
| `collect(0)` | nothing |

## Step 3: Give the fee a class of its own {#fees}

> Think first: What changes when the price does?

One class does. The front asks a fee rule for the price. That's the **strategy pattern**: a rule you can swap.

{{code: FlatFee}}

## The final design {#final}

{{figure: map}}

{{figure: flow-leave}}

## In the interview {#interview}

Say who owns the hooks before you write code.

{{levels}}

## Recap {#recap}

{{check-yourself}}

## Go deeper {#go-deeper}

### Two desks at once {#two-desks}

Both desks can find hook 0 free. Finding it and taking it go under one lock.

```java
synchronized int leave(String guest) {
    return rack.hang(guest);
}
```

```python
def leave(self, guest):
    with self._lock:
        return self._rack.hang(guest)
```

### A two-hour round {#plan}

Build the rack first.

{{timeplan}}
