class Solution {
    public int[] findAnagrams(String s, String p) {
        int size = p.length(), n = s.length();
        char[] target = p.toCharArray();
        Arrays.sort(target);
        List<Integer> result = new ArrayList<>();
        for (int start = 0; start <= n - size; start++) {
            char[] stretch = s.substring(start, start + size).toCharArray();
            Arrays.sort(stretch);
            if (Arrays.equals(stretch, target)) result.add(start);
        }
        return result.stream().mapToInt(Integer::intValue).toArray();
    }
}
