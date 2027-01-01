class Solution {
    public int countMixedContainers(int[] container, int[] timestamp, int[] limit) {
        int n = container.length;
        Set<Integer> risen = new HashSet<>();
        Set<Integer> fallen = new HashSet<>();
        for (int i = 0; i < n; i++) {
            int before = -1;
            for (int j = 0; j < n; j++) {
                if (container[j] == container[i] && timestamp[j] < timestamp[i]) {
                    if (before == -1 || timestamp[j] > timestamp[before]) before = j;
                }
            }
            if (before != -1) {
                if (limit[i] > limit[before]) risen.add(container[i]);
                else if (limit[i] < limit[before]) fallen.add(container[i]);
            }
        }
        Set<Integer> both = new HashSet<>(risen);
        both.retainAll(fallen);
        return both.size();
    }
}
