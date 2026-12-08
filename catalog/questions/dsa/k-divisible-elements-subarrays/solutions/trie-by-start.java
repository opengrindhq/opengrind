class Solution {
    public int countDistinct(int[] nums, int k, int p) {
        ArrayList<HashMap<Integer, Integer>> trie = new ArrayList<>();
        trie.add(new HashMap<>());
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            int node = 0;
            int divisible = 0;
            for (int end = start; end < nums.length; end++) {
                int x = nums[end];
                if (x % p == 0) {
                    divisible++;
                    if (divisible > k) break;
                }
                Integer child = trie.get(node).get(x);
                if (child == null) {
                    trie.add(new HashMap<>());
                    child = trie.size() - 1;
                    trie.get(node).put(x, child);
                    count++;
                }
                node = child;
            }
        }
        return count;
    }
}
