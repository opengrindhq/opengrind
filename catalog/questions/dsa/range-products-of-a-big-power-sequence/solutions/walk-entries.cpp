#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findProductsOfElements(vector<vector<long long>>& queries) {
        vector<int> answer;
        for (auto& q : queries) {
            long long start = q[0], end = q[1], mod = q[2];
            // Write out the big sequence one number at a time until the end position is reached.
            long long product = 1 % mod;
            long long position = 0;
            long long number = 1;
            while (position <= end) {
                vector<long long> powers;
                for (int bit = 0; (number >> bit) > 0; bit++) {
                    if ((number >> bit) & 1) powers.push_back(1LL << bit);
                }
                for (long long entry : powers) {
                    if (start <= position && position <= end) product = product * entry % mod;
                    position++;
                }
                number++;
            }
            answer.push_back((int)product);
        }
        return answer;
    }
};
