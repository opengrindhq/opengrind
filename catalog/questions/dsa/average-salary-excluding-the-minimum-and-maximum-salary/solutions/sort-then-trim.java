import java.util.Arrays;

class Solution {
    public double average(int[] salary) {
        int[] ordered = salary.clone(); // a sorted copy: the lowest is first, the highest is last
        Arrays.sort(ordered);
        int[] middle = Arrays.copyOfRange(ordered, 1, ordered.length - 1);
        long rest = 0;
        for (int value : middle) {
            rest += value;
        }
        int count = middle.length;
        double answer = (double) rest / count;
        return answer;
    }
}
