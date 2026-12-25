import java.util.Arrays;

class Solution {
    public boolean canBeEqual(int[] target, int[] arr) {
        int[] sortedTarget = target.clone();
        int[] sortedArr = arr.clone();
        Arrays.sort(sortedTarget);
        Arrays.sort(sortedArr);
        for (int i = 0; i < sortedTarget.length; i++) {
            if (sortedTarget[i] != sortedArr[i]) return false;
        }
        return true;
    }
}
