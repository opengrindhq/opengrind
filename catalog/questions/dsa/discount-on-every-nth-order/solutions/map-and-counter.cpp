#include <unordered_map>
#include <vector>
using namespace std;

class Cashier {
    int n;
    int discount;
    int served = 0;
    unordered_map<int, int> price;

public:
    Cashier(int n, int discount, vector<int>& products, vector<int>& prices) : n(n), discount(discount) {
        for (size_t i = 0; i < products.size(); ++i) price[products[i]] = prices[i];
    }

    double getBill(vector<int>& product, vector<int>& amount) {
        ++served;
        double bill = 0;
        for (size_t j = 0; j < product.size(); ++j) bill += (double)price[product[j]] * amount[j];
        if (served % n == 0) bill = bill * (100 - discount) / 100.0;
        return bill;
    }
};
