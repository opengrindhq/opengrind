class Solution {
    public int[] fullBloomFlowers(int[][] flowers, int[] people) {
        int[] answer = new int[people.length];
        for (int i = 0; i < people.length; i++) {
            int t = people[i];
            int inBloom = 0;
            for (int[] flower : flowers) {
                int start = flower[0], end = flower[1];
                if (start <= t && t <= end) inBloom++;  // both the first and the last day count
            }
            answer[i] = inBloom;
        }
        return answer;
    }
}
