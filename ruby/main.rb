# frozen_string_literal: true

require_relative 'config'
require_relative 'onepay_out'
require_relative 'fund_transfer'

class Main
  def self.execute
    # Partner get user account info
    # OnepayOut.new.po_get_account_info

    # Fund Trasnfer flow
    user_info = JSON.parse(OnepayOut.new.po_get_account_info)
    # user_info = account_response_example
    amount = user_info['amount'].to_s
    FundTransfer.new(user_info:, amount:).execute
  end

  private

  def self.account_response_example
    {
      'transaction_id' => '77AC20B635D7', 'account_id' => '666318942888',
      'receipt_card_number' => nil, 'receipt_acc_id' => '103000614434',
      'holder_name' => 'Nguyen Danh Hoang', 'swift_code' => 'ICBVVNVX',
      'receipt_bank_name' => 'VIETINBANK', 'amount' => 10000,
      'currency' => 'VND', 'create_time' => '20250825T113336Z',
      'update_time' => '20250825T113336Z', 'state' => 'approved',
      'response_code' => '00', 'message' => 'SUCCESSFUL', 'message_vi' => nil
    }
  end
end

Main.execute
