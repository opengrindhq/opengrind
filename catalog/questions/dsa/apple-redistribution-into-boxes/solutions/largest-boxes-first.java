class Solution {
    public int minimumBoxes(int[] apple, int[] capacity) {
        long need = 0;
        for (int a : apple) need += a;
        int[] boxes = capacity.clone();
        Arrays.sort(boxes);
        long held = 0;
        int count = 0;
        for (int i = boxes.length - 1; i >= 0 && held < need; i--) {
            held += boxes[i];
            count++;
        }
        return count;
    }
}
