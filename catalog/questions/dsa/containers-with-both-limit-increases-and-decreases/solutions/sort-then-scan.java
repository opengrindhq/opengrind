class Solution {
    public int countMixedContainers(int[] container, int[] timestamp, int[] limit) {
        int n = container.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> container[a] != container[b]
                ? Integer.compare(container[a], container[b])
                : Integer.compare(timestamp[a], timestamp[b]));
        int count = 0;
        int i = 0;
        while (i < n) {
            int cid = container[order[i]];
            boolean rose = false, fell = false;
            int j = i;
            while (j < n && container[order[j]] == cid) {
                if (j > i) {
                    int prev = limit[order[j - 1]];
                    int cur = limit[order[j]];
                    if (cur > prev) rose = true;
                    else if (cur < prev) fell = true;
                }
                j++;
            }
            if (rose && fell) count++;
            i = j;
        }
        return count;
    }
}
