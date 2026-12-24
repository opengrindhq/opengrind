class Solution {
    public int minJumps(int[] arr) {
        int last = arr.length - 1;
        Map<Integer, List<Integer>> byValue = new HashMap<>();
        for (int at = 0; at < arr.length; at++) {
            byValue.computeIfAbsent(arr[at], k -> new ArrayList<>()).add(at);
        }
        boolean[] seen = new boolean[arr.length];
        seen[0] = true;
        List<Integer> level = new ArrayList<>();
        level.add(0);
        int steps = 0;
        while (!level.isEmpty()) {
            List<Integer> following = new ArrayList<>();
            for (int i : level) {
                if (i == last) return steps;
                int[] neighbours = {i - 1, i + 1};
                for (int j : neighbours) {
                    if (j >= 0 && j <= last && !seen[j]) {
                        seen[j] = true;
                        following.add(j);
                    }
                }
                // Taking the group out means each value is expanded once, by the first index that reaches it.
                List<Integer> group = byValue.remove(arr[i]);
                if (group != null) {
                    for (int j : group) {
                        if (!seen[j]) {
                            seen[j] = true;
                            following.add(j);
                        }
                    }
                }
            }
            level = following;
            steps++;
        }
        return -1;
    }
}
