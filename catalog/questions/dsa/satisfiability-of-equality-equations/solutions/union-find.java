class Solution {
    private int[] parent;

    private int find(int letter) {
        while (parent[letter] != letter) {
            parent[letter] = parent[parent[letter]];  // halve the path as we go
            letter = parent[letter];
        }
        return letter;
    }

    public boolean equationsPossible(String[] equations) {
        parent = new int[26];
        for (int i = 0; i < 26; i++) parent[i] = i;
        for (String eq : equations) {
            if (eq.charAt(1) == '=') {
                int x = eq.charAt(0) - 'a', y = eq.charAt(3) - 'a';
                int rootX = find(x), rootY = find(y);
                parent[rootX] = rootY;
            }
        }
        for (String eq : equations) {
            if (eq.charAt(1) == '!') {
                int x = eq.charAt(0) - 'a', y = eq.charAt(3) - 'a';
                int rootX = find(x), rootY = find(y);
                if (rootX == rootY) return false;
            }
        }
        return true;
    }
}
