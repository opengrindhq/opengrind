class Solution {
    public List<Integer> partitionLabels(String s) {
        int[] last = new int[26];
        for (int i = 0; i < s.length(); i++) {
            last[s.charAt(i) - 'a'] = i;
        }
        List<Integer> sizes = new ArrayList<>();
        int start = 0, reach = 0;
        for (int i = 0; i < s.length(); i++) {
            reach = Math.max(reach, last[s.charAt(i) - 'a']);
            if (i == reach) {
                sizes.add(i - start + 1);
                start = i + 1;
            }
        }
        return sizes;
    }
}
