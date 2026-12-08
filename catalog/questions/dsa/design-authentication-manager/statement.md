Design an authentication manager that hands out tokens. Each token has a string id made of lowercase letters. Every token lasts `timeToLive` seconds from the moment it is issued or renewed. Times are given in seconds with each call.

When a token is issued at time `t`, it expires at time `t + timeToLive`. Renewing a token that is still valid at time `t` moves its expiry to `t + timeToLive`. Renewing a token that is no longer valid does nothing.

A token is valid up to its expiry time, but not at it. So a token that expires at time `t` is already gone for any other call made at time `t`.

Implement the `AuthenticationManager` class:

- `AuthenticationManager(timeToLive)` sets how long each token lasts.
- `generate(tokenId, currentTime)` issues a new token with that id at that time.
- `renew(tokenId, currentTime)` renews the token with that id, if it is still valid at that time. If no valid token has that id, nothing happens.
- `count_unexpired_tokens(currentTime)` returns how many tokens are still valid at that time.

## Constraints

- `1 <= timeToLive <= 10^8`
- `1 <= currentTime <= 10^8`
- `1 <= tokenId.length <= 5`, and `tokenId` has only lowercase letters.
- Every `generate` call uses a token id that no earlier `generate` call used.
- The `currentTime` of each call is larger than the `currentTime` of the call before it.
- There are at most 2000 calls in total, across all methods.
