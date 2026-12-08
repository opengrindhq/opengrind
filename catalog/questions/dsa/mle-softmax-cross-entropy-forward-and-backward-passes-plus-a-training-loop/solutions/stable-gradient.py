import math


def train_softmax(features: list[list[float]], labels: list[int], classes: int, steps: int, rate: float) -> list[float]:
    n = len(features)
    d = len(features[0])
    w = [[0.0] * d for _ in range(classes)]
    losses = []
    for _ in range(steps):
        grad = [[0.0] * d for _ in range(classes)]
        for i in range(n):
            x = features[i]
            z = [sum(w[c][k] * x[k] for k in range(d)) for c in range(classes)]
            m = max(z)
            e = [math.exp(v - m) for v in z]
            total = sum(e)
            for c in range(classes):
                err = e[c] / total - (1.0 if c == labels[i] else 0.0)
                for k in range(d):
                    grad[c][k] += err * x[k]
        for c in range(classes):
            for k in range(d):
                w[c][k] -= rate * grad[c][k] / n
        loss_sum = 0.0
        for i in range(n):
            x = features[i]
            z = [sum(w[c][k] * x[k] for k in range(d)) for c in range(classes)]
            m = max(z)
            total = sum(math.exp(v - m) for v in z)
            loss_sum += m + math.log(total) - z[labels[i]]
        losses.append(loss_sum / n)
    return losses
