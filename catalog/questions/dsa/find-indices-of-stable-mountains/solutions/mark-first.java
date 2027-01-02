class Solution {
    public int[] stableMountains(int[] height, int threshold) {
        boolean[] tall = new boolean[height.length];
        for (int k = 0; k < height.length; k++) tall[k] = height[k] > threshold;
        List<Integer> stable = new ArrayList<>();
        for (int i = 1; i < height.length; i++) {
            int front = i - 1;
            if (tall[front]) stable.add(i);
        }
        int[] result = new int[stable.size()];
        for (int j = 0; j < result.length; j++) result[j] = stable.get(j);
        return result;
    }
}
