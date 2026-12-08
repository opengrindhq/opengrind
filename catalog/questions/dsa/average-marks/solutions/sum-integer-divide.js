function averageMarks(initials, marks) {
    return initials.map((c, i) => c + " " + Math.floor((marks[i][0] + marks[i][1] + marks[i][2]) / 3));
}
