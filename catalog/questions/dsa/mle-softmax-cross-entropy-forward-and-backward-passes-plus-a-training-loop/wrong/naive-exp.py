import math


def train_softmax(features, labels, classes, steps, rate):
    # Wrong on purpose: exponentiates the raw scores without subtracting the row maximum.
    n = len(features)
    d = len(features[0])
    w = [[0.0] * d for _ in range(classes)]
    losses = []
    for _ in range(steps):
        grad = [[0.0] * d for _ in range(classes)]
        for i in range(n):
            x = features[i]
            z = [sum(w[c][k] * x[k] for k in range(d)) for c in range(classes)]
            e = [math.exp(v) for v in z]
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
            loss_sum += math.log(sum(math.exp(v) for v in z)) - z[labels[i]]
        losses.append(loss_sum / n)
    return losses
