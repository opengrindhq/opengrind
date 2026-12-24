A sporting event runs from second `0` to second `time`. You are given a list of video clips from it. Clip `i` is `clips[i] = [start_i, end_i]`: it shows the event from `start_i` to `end_i`.

Clips may overlap, repeat, or run on past `time`. They are in no particular order. You may cut a clip into pieces and use only some of them; it still counts as one clip.

Return the smallest number of clips that together show the whole event from `0` to `time`, with no gap. If even all the clips together leave a gap, return `-1`.

The picture shows the fourth example, with one bar for each clip.

<figure data-figure="question"></figure>

## Constraints

- `1 <= clips.length <= 100`
- `0 <= start_i <= end_i <= 100`
- `1 <= time <= 100`
