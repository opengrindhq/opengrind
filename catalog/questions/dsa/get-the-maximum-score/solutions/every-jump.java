import java.util.HashMap;
import java.util.Map;

class Solution {
    private int[] nums1;
    private int[] nums2;
    private Map<Integer, Integer> place1;
    private Map<Integer, Integer> place2;

    public int maxSum(int[] nums1, int[] nums2) {
        final long MOD = 1000000007L;
        this.nums1 = nums1;
        this.nums2 = nums2;
        place1 = places(nums1);
        place2 = places(nums2);
        long first = follow(1, 0);
        long second = follow(2, 0);
        return (int) (Math.max(first, second) % MOD);
    }

    private Map<Integer, Integer> places(int[] nums) {
        Map<Integer, Integer> place = new HashMap<>();
        for (int at = 0; at < nums.length; at++) {
            place.put(nums[at], at);
        }
        return place;
    }

    // The best a path can still collect, reading nums1 (row 1) or nums2 (row 2) from place start.
    private long follow(int row, int start) {
        int[] nums = row == 1 ? nums1 : nums2;
        int other = 3 - row;
        Map<Integer, Integer> place = other == 1 ? place1 : place2;
        long total = 0;
        long rest = 0;
        for (int at = start; at < nums.length; at++) {
            int value = nums[at];
            total += value;
            if (place.containsKey(value)) {
                long stay = follow(row, at + 1);
                long jump = follow(other, place.get(value) + 1);
                rest = Math.max(stay, jump);
                break;
            }
        }
        long path = total + rest;
        return path;
    }
}
