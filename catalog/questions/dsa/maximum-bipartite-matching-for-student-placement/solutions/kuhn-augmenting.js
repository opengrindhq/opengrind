function maxPlacements(mat) {
    const n = mat[0].length;
    const jobHolder = new Array(n).fill(-1);

    function trySearch(student, visited) {
        for (let job = 0; job < n; job++) {
            if (mat[student][job] === 1 && !visited[job]) {
                visited[job] = true;
                if (jobHolder[job] === -1 || trySearch(jobHolder[job], visited)) {
                    jobHolder[job] = student;
                    return true;
                }
            }
        }
        return false;
    }

    let placed = 0;
    for (let student = 0; student < mat.length; student++) {
        if (trySearch(student, new Array(n).fill(false))) placed++;
    }
    return placed;
}
