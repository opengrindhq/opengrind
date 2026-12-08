class Solution {
    public int[] countOfPeaks(int[] nums, int[][] queries) {
        int n = nums.length;
        int[] values = nums.clone();
        int[] flags = new int[n];
        int[] tree = new int[n + 1];
        List<Integer> answers = new ArrayList<>();

        for (int i = 1; i < n - 1; i++) {
            if (isPeak(values, i)) {
                flags[i] = 1;
                add(tree, i, 1);
            }
        }

        for (int[] query : queries) {
            if (query[0] == 1) {
                int l = query[1], r = query[2];
                answers.add(r - l < 2 ? 0 : prefix(tree, r - 1) - prefix(tree, l));
            } else {
                int index = query[1];
                values[index] = query[2];
                for (int i = index - 1; i <= index + 1; i++) {
                    if (i > 0 && i < n - 1) {
                        int now = isPeak(values, i) ? 1 : 0;
                        if (now != flags[i]) {
                            add(tree, i, now == 1 ? 1 : -1);
                            flags[i] = now;
                        }
                    }
                }
            }
        }

        int[] result = new int[answers.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = answers.get(i);
        }
        return result;
    }

    private boolean isPeak(int[] values, int i) {
        return values[i - 1] < values[i] && values[i] > values[i + 1];
    }

    private void add(int[] tree, int pos, int delta) {
        for (int i = pos + 1; i < tree.length; i += i & -i) {
            tree[i] += delta;
        }
    }

    private int prefix(int[] tree, int pos) {
        int total = 0;
        for (int i = pos + 1; i > 0; i -= i & -i) {
            total += tree[i];
        }
        return total;
    }
}
