Build a manager that issues tokens. Every token is valid for the same number of seconds, `timeToLive`, unless it is renewed. Each call gives the current time in seconds.

Implement the class `AuthenticationManager`:

- `AuthenticationManager(timeToLive)` starts with no tokens and sets how long each one lasts.
- `generate(tokenId, currentTime)` issues a new token with the id `tokenId`. It expires at `currentTime + timeToLive`.
- `renew(tokenId, currentTime)` moves the token's expiry to `currentTime + timeToLive`, if the token is still valid. If it has expired, or no token has that id, nothing happens.
- `count_unexpired_tokens(currentTime)` returns how many tokens are valid at `currentTime`.

A token is valid before its expiry time, but not at it. So a token that expires at 7 is already gone for a call at 7.

The picture shows the calls of the fourth example, where `timeToLive` is 5.

<figure data-figure="question"></figure>

## Constraints

- `1 <= timeToLive <= 10^8`
- `1 <= currentTime <= 10^8`
- `1 <= tokenId.length <= 5`, and `tokenId` has only lowercase letters.
- Every `generate` call uses an id that no earlier `generate` call used.
- The `currentTime` of each call is at least that of the call before it. Two calls can come in the same second.
- There are at most 2000 calls in total, the constructor included.
