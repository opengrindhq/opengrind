class Solution {
    public int[] sortByParitySlots(int[] nums) {
        int[] result = nums.clone();
        int oddSlot = 1;
        for (int evenSlot = 0; evenSlot < result.length; evenSlot += 2) {
            if (result[evenSlot] % 2 == 1) {
                while (result[oddSlot] % 2 == 1) oddSlot += 2;
                int temp = result[evenSlot];
                result[evenSlot] = result[oddSlot];
                result[oddSlot] = temp;
            }
        }
        return result;
    }
}
