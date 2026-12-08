class Solution {
    public int[] moveAndRead(int[] values, int[][] queries) {
        List<Integer> arr = new ArrayList<>();
        for (int x : values) arr.add(x);
        List<Integer> answers = new ArrayList<>();
        for (int[] q : queries) {
            if (q[0] == 1) {
                arr.remove(Integer.valueOf(q[1]));
                int target = arr.indexOf(q[2]);
                arr.add(target, q[1]);
            } else {
                answers.add(arr.get(q[1]));
            }
        }
        int[] out = new int[answers.size()];
        for (int i = 0; i < out.length; i++) out[i] = answers.get(i);
        return out;
    }
}
