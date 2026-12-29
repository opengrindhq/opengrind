#include <cctype>
#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    string discountPrices(string sentence, int discount) {
        long long keep = 100 - discount;  // cents left of every dollar
        istringstream in(sentence);
        string word, result;
        while (in >> word) {
            if (!result.empty()) result += ' ';
            if (isPrice(word)) {
                long long cents = stoll(word.substr(1)) * keep;
                long long dollars = cents / 100;
                long long rest = cents % 100;
                result += "$" + to_string(dollars) + (rest < 10 ? ".0" : ".") + to_string(rest);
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
