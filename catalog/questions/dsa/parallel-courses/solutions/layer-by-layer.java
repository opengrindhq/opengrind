class Solution {
    public int minimumSemesters(int n, int[][] relations) {
        List<List<Integer>> unlocks = new ArrayList<>();
        for (int c = 0; c <= n; c++) unlocks.add(new ArrayList<>());
        int[] waiting = new int[n + 1]; // how many prerequisites of each course are not taken yet
        for (int[] r : relations) {
            unlocks.get(r[0]).add(r[1]);
            waiting[r[1]]++;
        }
        List<Integer> ready = new ArrayList<>();
        for (int c = 1; c <= n; c++) {
            if (waiting[c] == 0) ready.add(c);
        }
        int semesters = 0, taken = 0;
        while (!ready.isEmpty()) {
            semesters++;
            List<Integer> took = ready; // this semester takes everything that was ready when it began
            ready = new ArrayList<>(); // what opens now has to wait for the next semester
            for (int c : took) {
                taken++;
                for (int later : unlocks.get(c)) {
                    waiting[later]--;
                    if (waiting[later] == 0) ready.add(later);
                }
            }
        }
        // A course never taken waits on another one never taken, so there is a loop.
        return taken == n ? semesters : -1;
    }
}
