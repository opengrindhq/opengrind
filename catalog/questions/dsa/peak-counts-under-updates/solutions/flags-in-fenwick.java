class Solution {
    public int[] countOfPeaks(int[] nums, int[][] queries) {
        int n = nums.length;
        int[] values = nums.clone();
        int[] flags = new int[n];
        int[] tree = new int[n + 1];
        List<Integer> answer = new ArrayList<>();

        for (int i = 1; i < n - 1; i++) {
            if (isPeak(values, i)) {
                flags[i] = 1;
                add(tree, i, 1);
            }
        }

        for (int[] query : queries) {
            int kind = query[0], a = query[1], b = query[2];
            if (kind == 1) {
                int count = 0;
                // With no index strictly inside the range, there is nothing to count.
                if (b - a >= 2) {
                    int upToEnd = prefix(tree, b - 1);
                    int upToStart = prefix(tree, a);
                    count = upToEnd - upToStart;
                }
                answer.add(count);
            } else {
                values[a] = b;
                // Only the changed index and its two neighbours can change status.
                for (int i = a - 1; i <= a + 1; i++) {
                    if (i > 0 && i < n - 1) {
                        int now = isPeak(values, i) ? 1 : 0;
                        int change = now - flags[i];
                        if (change != 0) {
                            flags[i] = now;
                            add(tree, i, change);
                        }
                    }
                }
            }
        }

        int[] result = new int[answer.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = answer.get(i);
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
