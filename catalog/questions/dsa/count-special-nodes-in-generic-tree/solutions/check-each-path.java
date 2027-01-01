class Solution {
    public int countSpecialNodes(int[] encoding) {
        int n = encoding.length / 2;
        List<Integer> values = new ArrayList<>();
        values.add(encoding[0]);
        List<Integer> parent = new ArrayList<>();
        parent.add(-1);
        int pos = 1;
        for (int node = 0; node < n; node++) {
            int k = encoding[pos++];
            for (int j = 0; j < k; j++) {
                values.add(encoding[pos++]);
                parent.add(node);
            }
        }
        int count = 0;
        for (int i = 0; i < n; i++) {
            List<Integer> path = new ArrayList<>();
            int up = i;
            while (up != -1) {
                path.add(up);
                up = parent.get(up);
            }
            Set<Integer> different = new HashSet<>();
            for (int p : path) different.add(values.get(p));
            if (different.size() == path.size()) count++;
        }
        return count;
    }
}
