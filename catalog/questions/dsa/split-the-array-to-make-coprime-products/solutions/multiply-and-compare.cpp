#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // C++ has no built-in big integer. A Big holds one in pieces of 32 bits, the lowest piece first.
    using Big = vector<unsigned int>;

    static void trim(Big& a) {
        while (!a.empty() && a.back() == 0) a.pop_back();
    }

    static void multiply(Big& a, unsigned int x) {
        unsigned long long carry = 0;
        for (unsigned int& piece : a) {
            carry += (unsigned long long)piece * x;
            piece = (unsigned int)carry;
            carry >>= 32;
        }
        if (carry > 0) a.push_back((unsigned int)carry);
    }

    static void divide(Big& a, unsigned int x) {
        unsigned long long rest = 0;
        for (int k = (int)a.size() - 1; k >= 0; k--) {
            rest = (rest << 32) | a[k];
            a[k] = (unsigned int)(rest / x);
            rest %= x;
        }
        trim(a);
    }

    static bool less(const Big& a, const Big& b) {
        if (a.size() != b.size()) return a.size() < b.size();
        return lexicographical_compare(a.rbegin(), a.rend(), b.rbegin(), b.rend());
    }

    // Takes b away from a, where a is at least b.
    static void subtract(Big& a, const Big& b) {
        long long borrow = 0;
        for (size_t k = 0; k < a.size(); k++) {
            long long piece = (long long)a[k] - borrow - (k < b.size() ? b[k] : 0);
            borrow = piece < 0;
            a[k] = (unsigned int)(piece + (borrow << 32));
        }
        trim(a);
    }

    static bool even(const Big& a) { return a[0] % 2 == 0; }

    // The gcd by halving and subtracting, which needs no division of one big number by another.
    static Big gcd(Big a, Big b) {
        int twos = 0;
        while (even(a) && even(b)) {
            divide(a, 2);
            divide(b, 2);
            twos++;
        }
        while (!b.empty()) {
            while (even(a)) divide(a, 2);
            while (even(b)) divide(b, 2);
            if (less(b, a)) swap(a, b);
            subtract(b, a);
        }
        while (twos-- > 0) multiply(a, 2);
        return a;
    }

public:
    int findValidSplit(vector<int>& nums) {
        Big total = {1};
        for (int x : nums) multiply(total, x);
        Big left = {1}, right = total;
        for (int i = 0; i + 1 < (int)nums.size(); i++) {
            multiply(left, nums[i]);
            divide(right, nums[i]);  // now total divided by left
            Big shared = gcd(left, right);
            if (shared == Big{1}) return i;
        }
        return -1;
    }
};
