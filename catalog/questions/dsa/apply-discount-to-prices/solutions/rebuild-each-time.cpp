#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string discountPrices(string sentence, int discount) {
        long long keep = 100 - discount;
        size_t start = 0;
        while (start < sentence.size()) {
            size_t end = start;
            while (end < sentence.size() && sentence[end] != ' ') end++;
            string word = sentence.substr(start, end - start);
            string newWord = word;
            if (isPrice(word)) {
                long long cents = stoll(word.substr(1)) * keep;
                long long rest = cents % 100;
                newWord = "$" + to_string(cents / 100) + (rest < 10 ? ".0" : ".") + to_string(rest);
                string front = sentence.substr(0, start);
                string back = sentence.substr(end);
                sentence = front + newWord + back;  // copies every character
            }
            start += newWord.size() + 1;  // past the new word and its space
        }
        return sentence;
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
