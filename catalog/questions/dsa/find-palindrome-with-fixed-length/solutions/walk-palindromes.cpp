#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> kthPalindrome(vector<int>& queries, int intLength) {
        int halfLen = (intLength + 1) / 2;
        long long smallestHalf = 1;
        for (int i = 1; i < halfLen; i++) smallestHalf *= 10;
        vector<long long> answer;
        for (int k : queries) {
            long long found = -1;
            int seen = 0;
            // Walk every palindrome of this length from the smallest, and stop at the k-th.
            for (long long half = smallestHalf; half < 10 * smallestHalf; half++) {
                string front = to_string(half);
                string back(front.rbegin(), front.rend());
                // An odd length has one middle digit, and front already holds it.
                if (intLength % 2 == 1) back = back.substr(1);
                string palindrome = front + back;
                seen++;
                if (seen == k) {
                    found = stoll(palindrome);
                    break;
                }
            }
            answer.push_back(found);
        }
        return answer;
    }
};
