class Solution {
    public int countDistinctSubstrings(String s) {
        HashMap<Integer, Integer> children = new HashMap<>();
        int count = 0;
        for (int start = 0; start < s.length(); start++) {
            int node = 0;
            for (int i = start; i < s.length(); i++) {
                int key = node * 26 + (s.charAt(i) - 'a');
                Integer child = children.get(key);
                if (child == null) {
                    count++;
                    child = count;
                    children.put(key, child);
                }
                node = child;
            }
        }
        return count + 1;
    }
}
