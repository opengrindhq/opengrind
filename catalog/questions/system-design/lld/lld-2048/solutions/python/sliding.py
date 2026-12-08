from dataclasses import dataclass


@dataclass
class SlideResult:
    values: list
    gain: int


class LineSlider:
    """Slides one list of values toward its front and merges pairs, knowing nothing of the grid."""

    def slide(self, line, rule):
        out = []
        gain = 0
        last_is_fresh = False
        for value in line:
            if value == 0:
                continue
            if out and not last_is_fresh and rule.merges(out[-1], value):
                out[-1] = rule.result(out[-1], value)
                gain += out[-1]
                last_is_fresh = True
            else:
                out.append(value)
                last_is_fresh = False
        out += [0] * (len(line) - len(out))
        return SlideResult(out, gain)
