class Solution {
    public int[] commonFriends(int[][] friends, int a, int b) {
        Set<Integer> theirs = new HashSet<>();
        for (int x : friends[b]) theirs.add(x);
        List<Integer> out = new ArrayList<>();
        for (int x : friends[a]) {
            if (theirs.contains(x)) out.add(x);
        }
        Collections.sort(out);
        int[] result = new int[out.size()];
        for (int i = 0; i < result.length; i++) result[i] = out.get(i);
        return result;
    }
}
