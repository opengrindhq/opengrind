class Solution {
    public int minNumberOfSemesters(int n, int[][] relations, int k) {
        // A set of courses is one number: course c + 1 is the bit 1 << c.
        int[] need = new int[n];
        for (int[] r : relations) need[r[1] - 1] |= 1 << (r[0] - 1);
        int full = (1 << n) - 1;
        int unreached = n + 1;
        int[] best = new int[1 << n]; // fewest semesters that finish exactly this set
        Arrays.fill(best, unreached);
        best[0] = 0;
        for (int done = 0; done < full; done++) {
            if (best[done] == unreached) continue;
            int openCourses = 0;
            for (int c = 0; c < n; c++) {
                if (((done >> c) & 1) == 0 && (need[c] & done) == need[c]) openCourses |= 1 << c;
            }
            int take = Math.min(k, Integer.bitCount(openCourses)); // finishing more courses never hurts, so fill the semester
            int semesters = best[done] + 1;
            for (int pick = openCourses; pick > 0; pick = (pick - 1) & openCourses) {
                if (Integer.bitCount(pick) != take) continue;
                int after = done | pick;
                best[after] = Math.min(best[after], semesters);
            }
        }
        return best[full];
    }
}
