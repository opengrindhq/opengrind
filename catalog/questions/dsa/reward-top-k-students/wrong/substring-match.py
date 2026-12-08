def top_students(positive_feedback, negative_feedback, report, student_id, k):
    # Wrong on purpose: a feedback word counts when it appears anywhere inside the report, even in a longer word.
    points = {}
    for sid, text in zip(student_id, report):
        score = 0
        for word in positive_feedback:
            if word in text:
                score += 3
        for word in negative_feedback:
            if word in text:
                score -= 1
        points[sid] = score
    ranked = sorted(student_id, key=lambda sid: (-points[sid], sid))
    return ranked[:k]
