class Solution {
    public int findCircleNum(int[][] isConnected) {
        int n = isConnected.length;
        int[] label = new int[n];
        for (int i = 0; i < n; i++) label[i] = i;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    if (isConnected[i][j] == 1 && label[j] < label[i]) {
                        label[i] = label[j];
                        changed = true;
                    }
                }
            }
        }
        Set<Integer> distinct = new HashSet<>();
        for (int x : label) distinct.add(x);
        return distinct.size();
    }
}
