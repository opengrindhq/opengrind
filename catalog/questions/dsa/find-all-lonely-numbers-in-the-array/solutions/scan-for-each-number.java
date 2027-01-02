class Solution {
    public int[] findLonely(int[] nums) {
        List<Integer> lonely = new ArrayList<>();
        for (int x : nums) {
            int below = x - 1;
            int above = x + 1;
            int copies = 0;
            int touching = 0;
            for (int other : nums) {
                if (other == x) {
                    copies++;
                } else if (other == below || other == above) {
                    touching++;
                }
            }
            if (copies == 1 && touching == 0) {
                lonely.add(x);
            }
        }
        int[] answer = new int[lonely.size()];
        for (int i = 0; i < answer.length; i++) {
            answer[i] = lonely.get(i);
        }
        return answer;
    }
}
