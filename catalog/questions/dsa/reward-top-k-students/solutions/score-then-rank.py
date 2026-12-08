def top_students(positive_feedback, negative_feedback, report, student_id, k):
    good = set(positive_feedback)
    bad = set(negative_feedback)
    points = {}
    for sid, text in zip(student_id, report):
        score = 0
        for word in text.split():
            if word in good:
                score += 3
            elif word in bad:
                score -= 1
        points[sid] = score
    ranked = sorted(student_id, key=lambda sid: (-points[sid], sid))
    return ranked[:k]
