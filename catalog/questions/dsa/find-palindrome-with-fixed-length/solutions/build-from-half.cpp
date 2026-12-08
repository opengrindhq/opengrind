#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> kthPalindrome(vector<int>& queries, int intLength) {
        int halfLen = (intLength + 1) / 2;
        long long smallestHalf = 1;
        for (int i = 1; i < halfLen; i++) smallestHalf *= 10;
        long long count = 9 * smallestHalf;  // one palindrome for each half from smallestHalf up
        vector<long long> answer;
        answer.reserve(queries.size());
        for (int k : queries) {
            if (k > count) {
                answer.push_back(-1);
                continue;
            }
            string s = to_string(smallestHalf + k - 1);
            // For an odd length, skip the middle digit (the last digit of s) when copying the half back.
            string mirrored = s + string(s.rbegin() + (intLength % 2), s.rend());
            answer.push_back(stoll(mirrored));
        }
        return answer;
    }
};
