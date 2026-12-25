#include <string>
using namespace std;

class Solution {
public:
    string sortVowels(string s) {
        const string order = "AEIOUaeiou";  // in code order: uppercase letters come before lowercase ones
        int counts[128] = {0};
        for (char ch : s) {
            if (order.find(ch) != string::npos) counts[(unsigned char)ch]++;
        }
        // Each vowel, in code order, repeated as many times as it appeared.
        string pool;
        for (char v : order) pool.append(counts[(unsigned char)v], v);
        size_t taken = 0;
        string out;
        for (char ch : s) {
            char put = ch;  // a consonant stays where it is
            if (order.find(ch) != string::npos) put = pool[taken++];
            out.push_back(put);
        }
        return out;
    }
};
