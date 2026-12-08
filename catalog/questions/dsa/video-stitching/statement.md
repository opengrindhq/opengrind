A sporting event lasted `time` seconds, so it spans the stretch from `0` to `time`. You are given video clips from the event. Clip `i` is described by `clips[i] = [start_i, end_i]`, meaning it shows the event from `start_i` to `end_i`. Clips may overlap, and they may have any length.

You may cut a clip into pieces, so a clip is useful for whatever part of the event it shows.

Return the fewest clips you need so that together they cover the whole stretch from `0` to `time`. If no set of clips can do it, return `-1`.

## Constraints

- `1 <= clips.length <= 100`
- `0 <= start_i <= end_i <= 100`
- `1 <= time <= 100`
