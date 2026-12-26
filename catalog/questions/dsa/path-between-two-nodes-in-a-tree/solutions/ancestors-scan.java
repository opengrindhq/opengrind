class Solution {
    public int[] pathBetween(int[] parent, int n1, int n2) {
        List<Integer> ancestors = new ArrayList<>();
        for (int x = n1; x != -1; x = parent[x]) ancestors.add(x);
        List<Integer> below = new ArrayList<>();
        int y = n2;
        while (!ancestors.contains(y)) {
            below.add(y);
            y = parent[y];
        }
        List<Integer> up = new ArrayList<>(ancestors.subList(0, ancestors.indexOf(y) + 1));
        for (int i = below.size() - 1; i >= 0; i--) up.add(below.get(i));
        int[] out = new int[up.size()];
        for (int i = 0; i < out.length; i++) out[i] = up.get(i);
        return out;
    }
}
