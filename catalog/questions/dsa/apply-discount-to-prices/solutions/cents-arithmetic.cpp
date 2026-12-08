#include <cctype>
#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    string discountPrices(string sentence, int discount) {
        long long keep = 100 - discount;
        istringstream in(sentence);
        string word, result;
        bool first = true;
        while (in >> word) {
            if (!first) result += ' ';
            first = false;
            if (isPrice(word)) {
                long long cents = stoll(word.substr(1)) * keep;
                string digits = to_string(cents % 100);
                if (digits.size() < 2) digits = "0" + digits;
                result += "$" + to_string(cents / 100) + "." + digits;
            } else {
                result += word;
            }
        }
        return result;
    }

private:
    bool isPrice(const string& word) {
        if (word.size() < 2 || word[0] != '$') return false;
        for (size_t i = 1; i < word.size(); i++) {
            if (!isdigit((unsigned char)word[i])) return false;
        }
        return true;
    }
};
