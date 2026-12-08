class Solution {
    private int[] parent;

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    public int[] groupStrings(String[] words) {
        int n = words.length;
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        Map<Integer, Integer> owner = new HashMap<>();  // key -> the first word seen with it
        for (int i = 0; i < n; i++) {
            int mask = 0;
            for (char ch : words[i].toCharArray()) mask |= 1 << (ch - 'a');
            List<Integer> keys = new ArrayList<>();
            keys.add(mask);
            for (int b = 0; b < 26; b++)
                if ((mask >> b & 1) == 1) keys.add(mask & ~(1 << b));
            for (int key : keys) {
                Integer first = owner.get(key);
                if (first == null) owner.put(key, i);
                else parent[find(i)] = find(first);
            }
        }
        Map<Integer, Integer> sizes = new HashMap<>();
        for (int i = 0; i < n; i++) sizes.merge(find(i), 1, Integer::sum);
        int largest = 0;
        for (int s : sizes.values()) largest = Math.max(largest, s);
        return new int[]{sizes.size(), largest};
    }
}
