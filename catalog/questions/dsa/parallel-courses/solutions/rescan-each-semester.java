class Solution {
    public int minimumSemesters(int n, int[][] relations) {
        boolean[] done = new boolean[n + 1];
        int finished = 0, semesters = 0;
        while (finished < n) {
            List<Integer> took = new ArrayList<>(); // what this semester takes
            List<Integer> skipped = new ArrayList<>(); // what it checks and has to leave for a later semester
            for (int c = 1; c <= n; c++) {
                if (done[c]) continue;
                boolean blocked = false;
                for (int[] r : relations) {
                    if (r[1] == c && !done[r[0]]) {
                        blocked = true;
                        break;
                    }
                }
                if (blocked) skipped.add(c);
                else took.add(c);
            }
            if (took.isEmpty()) return -1; // nothing changed, so no later semester can take anything either
            for (int c : took) done[c] = true; // only now, so no course follows a prerequisite within one semester
            finished += took.size();
            semesters++;
        }
        return semesters;
    }
}
