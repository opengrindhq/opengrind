class Solution {
    public char nodeGender(long n, long k) {
        // false: the answer equals the gender of the node we stand on. true: it is the opposite.
        boolean flipped = false;
        while (n > 1) {
            if (k % 2 == 0) {  // a right child, the opposite of its parent
                flipped = !flipped;
            }
            k = (k + 1) / 2;  // the parent's position
            n--;
        }
        return flipped ? 'F' : 'M';
    }
}
