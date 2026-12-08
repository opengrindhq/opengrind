"""More accounts and tokens, against the seed data in the README."""
from depot.tests.tasks.signin.helpers import SigninTestCase


class SigninHiddenTest(SigninTestCase):

    def test_a_staff_login_lasts_eight_hours_too(self):
        response = self.login_as("lena.brandt@depot.test", "picker-pass-1")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["expiresAt"], "2027-03-15T17:00:00Z")

    def test_a_token_that_ran_out_must_sign_in_again(self):
        response = self.get_as(self.token_for(5, "CUSTOMER", "2027-03-15T08:00:00Z"), "/api/me")
        self.assertEqual(response.status_code, 401)
        self.assertEqual(response.json()["error"], "authentication required")

    def test_a_forged_token_must_sign_in_again(self):
        token = self.token_for(5, "CUSTOMER", "2027-03-15T12:00:00Z")
        forged = token[:-1] + ("B" if token.endswith("A") else "A")
        self.assertEqual(self.get_as(forged, "/api/me").status_code, 401)

    def test_a_token_for_later_today_still_works(self):
        response = self.get_as(self.token_for(5, "CUSTOMER", "2027-03-15T10:00:00Z"), "/api/me")
        self.assertEqual(response.status_code, 200)
        self.assertEqual(response.json()["email"], "june.park@mail.test")

    def test_a_picker_cannot_open_the_admin_pages(self):
        token = self.login("lena.brandt@depot.test", "picker-pass-1")
        self.assertEqual(self.post_as(token, "/api/admin/reservations/release").status_code, 403)

    def test_an_email_taken_in_other_capitals_is_refused(self):
        response = self.register(self.account("JUNE.PARK@mail.test", "another-pass", "June Park"))
        self.assertEqual(response.status_code, 409)

    def test_the_sign_up_profile_shows_the_email_in_lower_case(self):
        response = self.register(self.account("Kim.Lowe@Mail.test", "kettle-and-tea", "Kim Lowe"))
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["email"], "kim.lowe@mail.test")

    def test_the_new_staff_profile_matches_me(self):
        created = self.post_as(self.admin(), "/api/admin/users",
                               self.account("ravi.shah@depot.test", "manager-pass-2", "Ravi Shah", "MANAGER"))
        me = self.get_as(self.login("ravi.shah@depot.test", "manager-pass-2"), "/api/me")
        self.assertEqual(me.status_code, 200)
        self.assertEqual(created.json(), me.json())

    def test_an_admin_can_add_another_admin(self):
        response = self.post_as(self.admin(), "/api/admin/users",
                                self.account("noor.haddad@depot.test", "admin-pass-2", "Noor Haddad", "ADMIN"))
        self.assertEqual(response.status_code, 201)
        self.assertEqual(response.json()["role"], "ADMIN")
        token = self.login("noor.haddad@depot.test", "admin-pass-2")
        self.assertEqual(self.post_as(token, "/api/admin/reservations/release").status_code, 200)
