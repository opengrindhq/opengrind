class Solution {
    public int[] buildHashTable(int[] keys) {
        int m = keys.length;
        // -1 marks an empty slot; every key is non-negative, so it never clashes with a stored key.
        int[] table = new int[m];
        Arrays.fill(table, -1);
        for (int key : keys) {
            int i = key % m;
            while (table[i] != -1) {
                i = (i + 1) % m;
            }
            table[i] = key;
        }
        return table;
    }
}
