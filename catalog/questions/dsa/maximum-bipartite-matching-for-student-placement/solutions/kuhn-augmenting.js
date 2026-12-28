function maxPlacements(mat) {
    const n = mat[0].length;
    const jobHolder = new Array(n).fill(-1);

    function tryStudent(student, visited) {
        for (let job = 0; job < n; job++) {
            if (mat[student][job] === 1 && !visited[job]) {
                visited[job] = true;
                const holder = jobHolder[job];
                if (holder === -1 || tryStudent(holder, visited)) {
                    jobHolder[job] = student;
                    return true;
                }
            }
        }
        return false;
    }

    let placed = 0;
    for (let newcomer = 0; newcomer < mat.length; newcomer++) {
        const visited = new Array(n).fill(false);
        const gotJob = tryStudent(newcomer, visited);
        if (gotJob) placed++;
    }
    return placed;
}
