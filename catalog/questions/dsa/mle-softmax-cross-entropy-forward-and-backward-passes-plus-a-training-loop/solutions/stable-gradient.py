import math


def train_softmax(features: list[list[float]], labels: list[int], classes: int, steps: int, rate: float) -> list[float]:
    n = len(features)
    d = len(features[0])
    w = [[0.0] * d for _ in range(classes)]
    losses = []
    for _ in range(steps):
        slope_sum = gradient_sum(features, labels, w)
        for c in range(classes):
            w[c] = [weight - rate * g / n for weight, g in zip(w[c], slope_sum[c])]
        losses.append(mean_loss(features, labels, w))
    return losses


def gradient_sum(features: list[list[float]], labels: list[int], w: list[list[float]]) -> list[list[float]]:
    grad = [[0.0] * len(w[0]) for _ in w]
    for i in range(len(features)):
        x = features[i]
        score = [sum(weight * v for weight, v in zip(row, x)) for row in w]
        top = max(score)
        power = [math.exp(s - top) for s in score]
        total = sum(power)
        share = [p / total for p in power]
        truth = [1.0 if c == labels[i] else 0.0 for c in range(len(w))]
        error = [share[c] - truth[c] for c in range(len(w))]
        grad = [[g + e * v for g, v in zip(row, x)] for row, e in zip(grad, error)]
    return grad


def mean_loss(features: list[list[float]], labels: list[int], w: list[list[float]]) -> float:
    loss_sum = 0.0
    for i in range(len(features)):
        x = features[i]
        score = [sum(weight * v for weight, v in zip(row, x)) for row in w]
        top = max(score)
        below = [s - top for s in score]
        power = [math.exp(b) for b in below]  # the largest is e^0 = 1, so none overflows
        total = sum(power)
        gap = top - score[labels[i]]  # how far the true class is under the largest score
        row_loss = gap + math.log(total)
        loss_sum += row_loss
    return loss_sum / len(features)
