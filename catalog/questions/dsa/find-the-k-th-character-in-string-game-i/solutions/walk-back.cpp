class Solution {
public:
    char kthCharacter(int k) {
        int index = k - 1;  // count places from 0
        int size = 1;
        while (size < k) size *= 2;  // the length of the finished word
        int shifts = 0;
        while (size > 1) {
            int half = size / 2;  // the last operation still in play copied this many letters
            if (index >= half) {
                index -= half;  // go back to the letter this one was copied from
                shifts++;
            }
            size = half;  // undo that operation
        }
        return (char)('a' + shifts % 26);
    }
};
