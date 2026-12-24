class Solution {
    public int[] removeElement(int[] nums, int val) {
        java.util.List<Integer> result = new java.util.ArrayList<>();
        for (int number : nums) {
            result.add(number);
        }
        while (result.contains(val)) {
            int place = result.indexOf(val);
            result.remove(place); // every number after it moves one place left
        }
        int[] answer = new int[result.size()];
        for (int i = 0; i < answer.length; i++) {
            answer[i] = result.get(i);
        }
        return answer;
    }
}
