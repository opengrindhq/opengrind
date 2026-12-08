class Solution {
    public int[] pathBetween(int[] parent, int n1, int n2) {
        int depth1 = 0, depth2 = 0;
        for (int x = n1; parent[x] != -1; x = parent[x]) depth1++;
        for (int y = n2; parent[y] != -1; y = parent[y]) depth2++;
        int a = n1, b = n2;
        List<Integer> left = new ArrayList<>();
        List<Integer> right = new ArrayList<>();
        while (depth1 > depth2) { left.add(a); a = parent[a]; depth1--; }
        while (depth2 > depth1) { right.add(b); b = parent[b]; depth2--; }
        while (a != b) { left.add(a); right.add(b); a = parent[a]; b = parent[b]; }
        left.add(a);
        int[] out = new int[left.size() + right.size()];
        int k = 0;
        for (int x : left) out[k++] = x;
        for (int i = right.size() - 1; i >= 0; i--) out[k++] = right.get(i);
        return out;
    }
}
