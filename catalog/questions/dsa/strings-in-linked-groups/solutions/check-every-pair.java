class Solution {
    private int[] parent;

    private int find(int x) {
        while (parent[x] != x) x = parent[x];
        return x;
    }

    public int[] groupStrings(String[] words) {
        int n = words.length;
        int[] sets = new int[n];  // bit b is on when the word has letter b
        for (int i = 0; i < n; i++)
            for (char ch : words[i].toCharArray()) sets[i] |= 1 << (ch - 'a');
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int diff = Integer.bitCount(sets[i] ^ sets[j]);  // letters that only one of the two sets has
                boolean sameSize = words[i].length() == words[j].length();
                boolean linked = diff <= 1 || (diff == 2 && sameSize);
                if (linked) {
                    int rootI = find(i);
                    int rootJ = find(j);
                    parent[rootI] = rootJ;
                }
            }
        }
        Map<Integer, Integer> sizes = new HashMap<>();
        for (int i = 0; i < n; i++) sizes.merge(find(i), 1, Integer::sum);
        int largest = 0;
        for (int s : sizes.values()) largest = Math.max(largest, s);
        return new int[]{sizes.size(), largest};
    }
}
