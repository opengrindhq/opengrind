import json
import sys


def flatten_object(text: str) -> list[str]:
    # Wrong on purpose: an empty object is treated as a leaf and written as {}.
    sys.setrecursionlimit(10000)
    data = json.loads(text)
    out = []

    def walk(obj, prefix):
        for k, v in obj.items():
            if isinstance(v, dict) and v:
                walk(v, prefix + k + ".")
            else:
                out.append(prefix + k + "=" + json.dumps(v))

    walk(data, "")
    return out
